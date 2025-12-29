using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusCodeChecker.Services.Interfaces
{
    interface ITrueApiService
    {
        Task<string> GetCisesStatusInfo(string url, string code, string token);
        Task<string> SimpleSignIn(string url, string uuid, string data);
        Task<Tuple<string, string>> AuthKey(string url);
    }
}
