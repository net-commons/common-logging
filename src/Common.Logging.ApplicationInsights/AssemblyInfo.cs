using System.Reflection;
using System.Security;

[assembly: AssemblyProduct("Common Logging Framework Application Insights Adapter")]
[assembly: AssemblyTrademarkAttribute("Apache License, Version 2.0")]

// Application Insights does not allow Partially Trust Callers 
// it cannot set [assembly: AllowPartiallyTrustedCallers()] attribute and therefore does not use
// CommonAssemblyInfo.cs
