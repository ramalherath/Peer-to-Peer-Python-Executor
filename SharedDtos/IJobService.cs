using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDtos
{
    public interface IJobService
    {
        List<JobDto> GetAvailableJobs();

        JobDto DownloadJob(string jobId);

        void SubmitResult(JobResultDto result);
    }
}
