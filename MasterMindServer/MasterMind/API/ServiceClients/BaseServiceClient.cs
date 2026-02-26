using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;

namespace API.ServiceClients
{
    public abstract class BaseServiceClient<T> : ClientBase<T> where T : class
    {
        public readonly string _serviceHashKey;
        public readonly string _serviceUrl;

        protected BaseServiceClient(string serviceUrl, string serviceHashKey)
            : base(CreateBinding(), new EndpointAddress(serviceUrl))
        {
            _serviceHashKey = serviceHashKey;
            _serviceUrl = serviceUrl;
        }

        private static WSHttpBinding CreateBinding()
        {
            var binding = new WSHttpBinding(SecurityMode.Message)
            {
                Security = { Message = { ClientCredentialType = MessageCredentialType.Windows } }
            };
            return binding;
        }
    }
}