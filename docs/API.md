# API
Local only, base http://localhost:5080. Use Content-Type: application/json.

POST /api/calculate and POST /api/export/pdf or /api/export/csv

```json
{"value":5000000,"deposit":1000000,"rate":12,"months":120,"method":"reducing","fee":10000,"extra":5000,"extraStart":1,"resetMonth":25,"resetRate":14,"settlementFee":0}
```

Method is reducing or flat. For flat, extra, resetMonth and settlementFee must be zero. Amounts in LKR, rate in percent. Successful calculate returns principal, firstPayment, totalInterest, totalPaid, fees, payoffMonths, interestSaved, netSaved, effectiveRate and schedule. Exports return the selected attachment. Validation failures return HTTP 400 with error.

POST /api/affordability

```json
{"income":200000,"expenses":80000,"debt":20000,"monthlyPayment":50000,"targetRatio":40}
```

Returns debtRatio, incomeLeft, availableForLoan and withinBudget (user target, not a bank decision).

GET /api/products returns the official-source catalog snapshot.
