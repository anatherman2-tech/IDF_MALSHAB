using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class MalshabIdfService: IMalshabIdfService
    {
        string uri;
        public HttpClient client;
        public MalshabIdfService()
        {
            uri = "http://localhost:5004";
            client = new HttpClient();
        }
    }
}
