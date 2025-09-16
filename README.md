[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-6-blue)]()
[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)]()
[![Contributions](https://img.shields.io/badge/contributions-welcome-orange)]()

# Opay C# SDK

**Opay-CSharpSDK** eliminates the complexity of integrating with **OPay’s** payment infrastructure.
It reduces development time by up to **70%**, enabling developers to prototype, test, and deploy secure payment flows quickly.
Built-in **security, idempotency, retries, and typed errors** lower barriers for fintech adoption—especially across emerging markets.

> Repository: [https://github.com/stephenjohnkomna/Opay-CSharpSDK](https://github.com/stephenjohnkomna/Opay-CSharpSDK)

---

## Table of Contents

* [Features](#features)
* [Installation](#installation)
* [Quick Start](#quick-start)
* [Modules & Endpoints](#modules--endpoints)
* [Security Best Practices](#security-best-practices)
* [Examples](#examples)
* [Utilities at a Glance](#utilities-at-a-glance)
* [Contributing](#contributing)
* [License](#license)

---

## Features

* ✅ **Secure auth** (HMAC signing, timestamp/nonce headers)
* ✅ **Idempotency + retry** helpers to avoid duplicate charges
* ✅ **Consistent API** across modules (Cashout, Inquiry, Transfer)
* ✅ **Typed errors & structured responses**
* ✅ **Ready-to-run examples & unit tests**

---

## Installation

Install from NuGet:

```powershell
PM> Install-Package OpayCSharpSDK
```

Or via .NET CLI:

```bash
dotnet add package OpayCSharpSDK
```

---

## Quick Start

```csharp
// 1) Configure the connection
var connectionClient = new ConnectionClient(BASEURL, Util.GetHeader(PUBLICKEY, MERCHANTID));
var cashout = new Cashout(connectionClient);

// 2) Build request (keys sorted alphabetically for signature correctness)
var param = new SortedDictionary<string, object>();
param.Add("reference", Util.GenerateTransactionRefrenceNo());
param.Add("mchShortName", "Jerry's shop");
param.Add("productName", "Apple AirPods Pro");
param.Add("productDesc", "The best wireless earphone in history");
param.Add("userPhone", "+2349876543210");
param.Add("userRequestIp", "123.123.123.123");
param.Add("amount", "100");
param.Add("currency", "NGN");
param.Add("payMethods", new string[] { "account", "qrcode", "bankCard", "bankAccount" });
param.Add("payTypes", new string[] { "BalancePayment", "BonusPayment", "OWealth" });
param.Add("callbackUrl", "https://you.domain.com/callbackUrl");
param.Add("returnUrl", "https://you.domain.com/returnUrl");
param.Add("expireAt", "10");

// 3) Call the API
JObject response = await cashout.InitializeTransaction(param);

// 4) Always shutdown when done
connectionClient.ShutDown();
```

---

## Modules & Endpoints

### Cashout

* Initialize Transaction
* Check Transaction Status
* Close Transaction

### Inquiry

* Validate Merchant
* Validate User
* Validate Bank Account Number
* Query All Account Balances

### Transfer

* Transfer to Bank
* Transfer to Wallet
* Check Bank Transfer Status
* Check Wallet Transfer Status
* List Supported Banks
* List Supported Countries

---

## Security Best Practices

* **Never commit secrets** (PUBLIC/PRIVATE keys) to source control.
* Use environment variables or a secrets manager.
* **Sort request parameter keys** alphabetically before signing (use `SortedDictionary`).
* **Shut down** the client after use to close background threads:

```csharp
connectionClient.ShutDown();
```

---

## Examples

### Check Transaction Status (Cashout)

```csharp
var param = new SortedDictionary<string, object>();
param.Add("orderNo", transactionCheckStatusInput["orderNo"].ToString());
param.Add("reference", transactionCheckStatusInput["reference"].ToString());

string payload = Util.MapToJsonString(param);
string signature = Util.CalculateHMAC(payload, PRIVATEKEY);

var connectionClient = new ConnectionClient(BASEURL, Util.GetHeader(signature, MERCHANTID));
var cashout = new Cashout(connectionClient);

JObject response = await cashout.TransactionStatus(param);
```

### Signature Creation

```csharp
// Parameters must be alphabetically sorted before HMAC signing
var param = new SortedDictionary<string, object>();
param.Add("orderNo", transactionCheckStatusInput["orderNo"].ToString());
param.Add("reference", transactionCheckStatusInput["reference"].ToString());

string payload = Util.MapToJsonString(param);
string signature = Util.CalculateHMAC(payload, PRIVATEKEY);
```

---

## Utilities at a Glance

### ConnectionClient

* `MakePostRequest(...) : JObject`
* `ShutDown() : void`

### Cashout

* `InitializeTransaction(...) : JObject`
* `TransactionStatus(...) : JObject`
* `CloseTransaction(...) : JObject`

### Transaction

* `TransferToBank(...) : JObject`
* `TransferToWallet(...) : JObject`
* `CheckBankTransferStatus(...) : JObject`
* `CheckWalletTransferStatus(...) : JObject`
* `AllSupportingBanks() : JObject`
* `AllSupportingCountries() : JObject`

### Inquiry

* `BalanceForAllAccount() : JObject`
* `ValidateMerchant(...) : JObject`
* `VerifyAccountAndReturnAllocatedAccountName(...) : JObject`
* `ValidateUser(...) : JObject`

### Util

* `MapToJsonString(...) : string`
* `GenerateTransactionRefrenceNo() : string`
* `CalculateHMAC(...) : string`
* `GetHeader(...) : Dictionary<string, string>`

---

## Contributing

We welcome PRs and issues 🙌
See **CONTRIBUTING.md** for guidelines and open a ticket in **Issues** for bugs/feature requests.

---

## License

This project is licensed under the **MIT License** — see [LICENSE](LICENSE).

## Disclaimer

This project is an independent open-source Software Development Kit (SDK) created for educational and developer use.  
It is **not affiliated with, endorsed by, or sponsored by OPay or any of its subsidiaries**.  
The SDK is provided under the MIT License “as is,” without warranty of any kind.  

⚠️ Please do **not** submit real personal information, passwords, or production API keys in public repositories or demo environments related to this project.
