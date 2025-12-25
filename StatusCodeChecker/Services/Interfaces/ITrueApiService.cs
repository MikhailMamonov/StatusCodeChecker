using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusCodeChecker.Services.Interfaces
{
    interface ITrueApiService
    {
        Task<string> GetCisesStatusInfo(string code, string token);
        Task<string> SimpleSignIn(string uuid, string data);
    }
}
