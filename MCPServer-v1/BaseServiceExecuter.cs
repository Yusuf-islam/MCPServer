using System;
using System.Collections.Generic;
using System.Text;

namespace MCPServer_v1
{
    public class BaseServiceExecuter
    {
        public IHttpClientFactory IHttpClientFactory{ get; set; }
        public string BaseUrl { get; set; }
        public string Operation { get; set; }
        public string XAPIKey { get; set; }
    }
}
