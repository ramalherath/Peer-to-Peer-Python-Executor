using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SharedDtos;
using RestSharp;
using Newtonsoft.Json;

namespace Client_Desktop
{
    public class NetworkingWorker
    {
        private readonly string _registryBaseUrl;
        private readonly string _clientId;
        private readonly int _localRemotingPort;
        private bool _isRunning = false;
        private CancellationTokenSource _cts;
        public int JobsCompleted { get; private set; } = 0;

        public NetworkingWorker(string registryBaseUrl, string clientId, int localRemotingPort)
        {
            _registryBaseUrl = registryBaseUrl.TrimEnd('/');
            _clientId = clientId;
            _localRemotingPort = localRemotingPort;
        }

        public void Start()
        {
            _cts = new CancellationTokenSource();
            _isRunning = true;
            Task.Run(() => LoopAsync(_cts.Token));
        }

        public void Stop() { _cts.Cancel(); _isRunning = false; }

        private async Task LoopAsync(CancellationToken ct)
        {
            var client = new RestClient();
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    var ip = NetworkUtils.GetLocalIPAddress();
                    var reg = new { ClientId = _clientId, Ip = ip, Port = _localRemotingPort };
                    var request = new RestRequest($"{_registryBaseUrl}/api/clients/register", Method.Post)
                        .AddJsonBody(reg);
                    await client.ExecuteAsync(request, ct);

                    var getReq = new RestRequest($"{_registryBaseUrl}/api/clients", Method.Get);
                    var resp = await client.ExecuteAsync(getReq, ct);
                    var clients = JsonConvert.DeserializeObject<List<ClientInfo>>(resp.Content);

                    foreach (var c in clients)
                    {
                        if (c.ClientId == _clientId) continue;

                        try
                        {
                            var url = $"tcp://{c.Ip}:{c.Port}/JobService.rem";
                            var remote = (IJobService)Activator.GetObject(typeof(IJobService), url);
                            var jobs = remote.GetAvailableJobs();

                            foreach (var job in jobs)
                            {
                                var downloaded = remote.DownloadJob(job.JobId);
                                if (downloaded == null) continue;

                                var expected = CryptoUtils.Sha256(System.Text.Encoding.UTF8.GetBytes(downloaded.DataBase64));
                                if (!CryptoUtils.ConstantTimeCompare(expected, downloaded.HashSha256))
                                {
                                    await PostResultToRegistryAsync(downloaded.JobId, false, "Hash mismatch", _clientId, null);
                                    continue;
                                }

                                var script = TextEncodingUtils.Base64ToString(downloaded.DataBase64);

                                var execRes = PythonExecutor.ExecuteScript(script);


                                var resultDto = new JobResultDto
                                {
                                    JobId = downloaded.JobId,
                                    FromClientId = _clientId,
                                    ResultText = execRes.Success ? execRes.Output : null,
                                    Success = execRes.Success,
                                    ErrorMessage = execRes.Success ? null : execRes.Error,
                                    ResultBase64 = execRes.ResultBase64
                                };

                                try
                                {
                                    var ownerUrl = $"tcp://{c.Ip}:{c.Port}/JobService.rem";
                                    var ownerRemote = (IJobService)Activator.GetObject(typeof(IJobService), ownerUrl);
                                    ownerRemote.SubmitResult(resultDto);
                                }
                                catch (Exception)
                                {

                                }


                                await PostResultToRegistryAsync(
                                    resultDto.JobId,
                                    resultDto.Success,
                                    resultDto.ErrorMessage,
                                    _clientId,
                                    resultDto.ResultText,
                                    ownerClientId: downloaded.OwnerClientId,
                                    resultBase64: resultDto.ResultBase64);
                                JobsCompleted++;
                            }
                        }
                        catch (Exception)
                        {

                        }
                    }
                }
                catch (Exception)
                {

                }


                await Task.Delay(TimeSpan.FromSeconds(10), ct);
            }
        }

        private async Task PostResultToRegistryAsync(string jobId, bool success, string err, string fromClientId, string resultText, string ownerClientId = null, string resultBase64 = null)
        {
            try
            {
                var client = new RestClient();
                var body = new
                {
                    JobId = jobId ?? string.Empty,
                    FromClientId = fromClientId ?? string.Empty,
                    OwnerClientId = ownerClientId ?? string.Empty,
                    Success = success,
                    ErrorMessage = err ?? string.Empty,
                    ResultText = resultText ?? string.Empty,
                    ResultBase64 = resultBase64 ?? string.Empty
                };

                var req = new RestRequest($"{_registryBaseUrl}/api/jobresults", Method.Post)
                    .AddJsonBody(body);

                var resp = await client.ExecuteAsync(req);
                if (!resp.IsSuccessful)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to POST job result {jobId} to registry: {resp.StatusCode} {resp.Content}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception posting result to registry: {ex}");
            }
        }

    }
}
