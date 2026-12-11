#region License

/*
 * Copyright � 2002-2007 the original author or authors.
 * 
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

#endregion

using System;
using System.Configuration;
using System.Diagnostics;
using Common.TestUtil;
using Common.Logging.Configuration;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Common.Logging.Simple
{
    /// <summary>
    /// Exercises the TraceLogger implementation.
    /// </summary>
    /// <author>Mark Pollack</author>
    [TestFixture]
    public class TraceLoggerTests : AbstractSimpleLoggerTestsBase
    {
        protected override ILoggerFactoryAdapter GetLoggerFactoryAdapter()
        {
            return new TraceLoggerFactoryAdapter(CreateProperties());
        }

        /// <summary>
        /// Basic checks specific to ConsoleOutLogger
        /// </summary>
        [Test]
        public void AssertDefaultSettings()
        {
            ILog log = LogManager.GetCurrentClassLogger();
            ClassicAssert.IsNotNull(log);
            ClassicAssert.IsInstanceOf<TraceLogger>(log);

            // Can we call level checkers with no exceptions?
            ClassicAssert.IsTrue(log.IsTraceEnabled);
            ClassicAssert.IsTrue(log.IsDebugEnabled);
            ClassicAssert.IsTrue(log.IsInfoEnabled);
            ClassicAssert.IsTrue(log.IsWarnEnabled);
            ClassicAssert.IsTrue(log.IsErrorEnabled);
            ClassicAssert.IsTrue(log.IsFatalEnabled);
        }

        [Test]
        public void UsesTraceSource()
        {
            Console.WriteLine("Config:"+ ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath);

            ClassicAssert.AreEqual("FromAppConfig", ConfigurationManager.AppSettings["appConfigCheck"]);

            // just ensure, that <system.diagnostics> is configured for our test
#if !NETFRAMEWORK
            TraceConfiguration.Register();
#endif
            Trace.Refresh();
            TraceSource ts = new TraceSource("TraceLoggerTests", SourceLevels.All);
            ClassicAssert.AreEqual(1, ts.Listeners.Count);
            ClassicAssert.AreEqual(typeof(CapturingTraceListener), ts.Listeners[0].GetType());

            CapturingTraceListener.Events.Clear();
            ts.TraceEvent(TraceEventType.Information, 0, "message");
            ClassicAssert.AreEqual(TraceEventType.Information, CapturingTraceListener.Events[0].EventType);
            ClassicAssert.AreEqual("message", CapturingTraceListener.Events[0].FormattedMessage);

            // reset events and set loggerFactoryAdapter
            CapturingTraceListener.Events.Clear();
            NameValueCollection props = new NameValueCollection();
            props["useTraceSource"] = "TRUE";
            TraceLoggerFactoryAdapter adapter = new TraceLoggerFactoryAdapter(props);
            adapter.ShowDateTime = false;
            LogManager.Adapter = adapter;

            ILog log = LogManager.GetLogger("TraceLoggerTests");            
            log.WarnFormat("info {0}", "arg");
            ClassicAssert.AreEqual(TraceEventType.Warning, CapturingTraceListener.Events[0].EventType);
            ClassicAssert.AreEqual("[WARN]  TraceLoggerTests - info arg", CapturingTraceListener.Events[0].FormattedMessage);
        }
    }
}