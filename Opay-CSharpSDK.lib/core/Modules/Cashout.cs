using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using pay_integration_CSharpSDK.lib.core.Infrastructure;
using pay_integration_CSharpSDK.lib.core.Interfaces;
using pay_integration_CSharpSDK.lib.core.modules.Infrastructure;

namespace pay_integration_CSharpSDK.lib.core.Modules
{
    public class Cashout : ICashout
    {
    private IConnectionClient _connectionClient;


    public Cashout(IConnectionClient connectionClient)
    {
        this._connectionClient = connectionClient;
    }

    public Task<JObject> initializeTransaction(SortedDictionary<String, Object> param) {
            return _connectionClient.makePostRequestAsync(param, Endpoint.PAYMENT_PROVIDER_CHECKOUT_INITIALIZE_TRANSACTION);
    }

    public Task<JObject> transactionStatus(SortedDictionary<String, Object> param) {
            return _connectionClient.makePostRequestAsync(param, Endpoint.PAYMENT_PROVIDER_CHECKOUT_TRANSACTION_STATUS);
    }

    public Task<JObject> closeTransaction(SortedDictionary<String, Object> param) {
        return _connectionClient.makePostRequestAsync(param,Endpoint.PAYMENT_PROVIDER_CHECKOUT_CLOSE_TRANSACTION);
    }
    }
}