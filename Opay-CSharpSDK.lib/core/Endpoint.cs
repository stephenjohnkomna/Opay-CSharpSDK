using System;

namespace pay_integration_CSharpSDK.lib.core
{
    public class Endpoint
    {
         /* These are definition of all the endpoints required
        for a given Payment integrations.*/

    //CHECKOUT ENDPOINTS
    public static String PAYMENT_PROVIDER_CHECKOUT_INITIALIZE_TRANSACTION="/cashier/initialize";
    public static String PAYMENT_PROVIDER_CHECKOUT_TRANSACTION_STATUS="/cashier/status";
    public static String PAYMENT_PROVIDER_CHECKOUT_CLOSE_TRANSACTION="/cashier/status";

    //TRANSFER TO PAYMENT_PROVIDER WALLET ENDPOINTS
    public static String PAYMENT_PROVIDER_TRANSFER_TOWALLET="/transfer/toWallet";
    public static String PAYMENT_PROVIDER_TRANSFER_STATUS_TOWALLET="/transfer/status/toWallet";

    // ENDPOINT TO TRANSFER TO BANK
    public static String PAYMENT_PROVIDER_TRANSFER_TOBANKS="/transfer/toBank";
    public static String PAYMENT_PROVIDER_TRANSFER_STATUS_TOBANKS="/transfer/status/toBank";

    //ENDPOINT FOR TRANSFER COUNTRIES THAT PAYMENT_PROVIDER CURRENTLY SUPPORT
    public static String PAYMENT_PROVIDER_TRANSFER_SUPPORT_COUNTRIES="/countries";

    //ENDPOINT FOR BANKS THAT PAYMENT_PROVIDER CURRENTLY SUPPORTS
    public static String PAYMENT_PROVIDER_TRANSFER_SUPPORT_BANKS="/banks";


  // ENDPOINT FOR THE BALANCES OF ALL YOUR PAYMENT_PROVIDER ACCOUNTS
    public static String PAYMENT_PROVIDER_INQUIRY_BALANCE_FOR_ALL_ACCOUNT="/balance";

    // ENDPOINT TO VALIDATE(QUERY) PAYMENT_PROVIDER USER
    public static String PAYMENT_PROVIDER_INQUIRY_VALIDATE_USER="/info/user";

    // ENDPOINT TO VALIDATE(QUERY) PAYMENT_PROVIDER MERCHANT
    public static String PAYMENT_PROVIDER_INQUIRY_VALIDATE_MERCHANT="/info/merchant";

    //  verifies specified account number and returns allocated account name.
    public static String PAYMENT_PROVIDER_INQUIRY_VERIFY_ACCOUNT_AND_RETURN_ALLOCATEDACCOUNTNAME="/verification/accountNumber/resolve";
    }
}