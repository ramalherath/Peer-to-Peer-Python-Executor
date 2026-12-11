using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using SharedDtos;
using System.Runtime.Remoting.Channels.Tcp;

namespace Client_Desktop
{
    public class JobServiceHost : MarshalByRefObject, IJobService
    {
        private readonly object _lock = new object();
        private readonly Dictionary<string, JobDto> _jobs = new Dictionary<string, JobDto>();
        private readonly List<JobResultDto> _results = new List<JobResultDto>();
        public event Action<JobResultDto> OnResultReceived;

        public List<JobDto> GetAvailableJobs()
        {
            lock (_lock)
            {
                return _jobs.Values.Where(j => !j.Taken).Select(CloneJobDto).ToList();
            }
        }

        public JobDto DownloadJob(string jobId)
        {
            lock (_lock)
            {
                if (_jobs.TryGetValue(jobId, out var job) && !job.Taken)
                {
                    job.Taken = true;
                    return CloneJobDto(job);
                }
                return null;
            }
        }

        public void SubmitResult(JobResultDto result)
        {
            lock (_lock)
            {
                _results.Add(result);
            }
            OnResultReceived?.Invoke(result);
        }

        private JobDto CloneJobDto(JobDto j) => new JobDto
        {
            JobId = j.JobId,
            OwnerClientId = j.OwnerClientId,
            DataBase64 = j.DataBase64,
            HashSha256 = j.HashSha256,
            CreatedAtUtc = j.CreatedAtUtc,
            Taken = j.Taken
        };

        public string PublishJob(string base64Script, byte[] sha256, string ownerClientId)
        {
            var id = Guid.NewGuid().ToString();
            var j = new JobDto { JobId = id, OwnerClientId = ownerClientId, DataBase64 = base64Script, HashSha256 = sha256, CreatedAtUtc = DateTime.UtcNow, Taken = false };
            lock (_lock) { _jobs[id] = j; }
            return id;
        }
    }

    public static class RemotingHostHelper
    {
        public static TcpChannel StartTcpRemotingHost(int port, string serviceName, JobServiceHost instance)
        {
            var channel = new TcpChannel(port);
            ChannelServices.RegisterChannel(channel, false);
            RemotingServices.Marshal(instance, serviceName);
            return channel;
        }
    }
}
