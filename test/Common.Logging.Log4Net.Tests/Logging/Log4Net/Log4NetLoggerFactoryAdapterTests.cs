#region License

/*
 * Copyright 2002-2009 the original author or authors.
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
using Common.Logging.Configuration;
using System.Reflection;
using log4net.Appender;
using log4net.Config;
using log4net.Core;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using Moq;

namespace Common.Logging.Log4Net
{
    /// <summary>
    /// </summary>
    /// <author>Erich Eichinger</author>
    [TestFixture]
    public class Log4NetLoggerFactoryAdapterTests
    {
        public class TestLog4NetLoggerFactoryAdapter : Log4NetLoggerFactoryAdapter
        {
            public TestLog4NetLoggerFactoryAdapter(NameValueCollection properties, ILog4NetRuntime runtime)
                : base(properties, runtime)
            { }
        }

        public class TestAppender : AppenderSkeleton
        {
            public LoggingEvent LastLoggingEvent;

            protected override void Append(LoggingEvent loggingEvent)
            {
                loggingEvent.Fix = FixFlags.LocationInfo;
                LastLoggingEvent = loggingEvent;
            }
        }

        [Test]
        public void InitWithProperties()
        {
            Mock<Log4NetLoggerFactoryAdapter.ILog4NetRuntime> mock = new Mock<Log4NetLoggerFactoryAdapter.ILog4NetRuntime>(MockBehavior.Strict);
            Log4NetLoggerFactoryAdapter.ILog4NetRuntime rt = mock.Object;

            string configFileName = new Uri(Assembly.GetExecutingAssembly().Location).AbsolutePath;

            MockSequence sequence = new MockSequence();
            mock.InSequence(sequence).Setup(r => r.XmlConfiguratorConfigure());
            mock.InSequence(sequence).Setup(r => r.XmlConfiguratorConfigure(configFileName));
            mock.InSequence(sequence).Setup(r => r.XmlConfiguratorConfigureAndWatch(configFileName));
            mock.InSequence(sequence).Setup(r => r.BasicConfiguratorConfigure());
            mock.InSequence(sequence).Setup(r => r.GetLogger("testLogger")).Returns(new Mock<log4net.ILog>().Object);

            Log4NetLoggerFactoryAdapter a;
            NameValueCollection props = new NameValueCollection();

            props["configType"] = "inLiNe";
            a = new TestLog4NetLoggerFactoryAdapter(props, rt);

            props["ConfigTYPE"] = "fiLe";
            props["CONFIGFILE"] = configFileName;
            a = new TestLog4NetLoggerFactoryAdapter(props, rt);

            props["ConfigTYPE"] = "fiLe-WATCH";
            props["CONFIGFILE"] = configFileName;
            a = new TestLog4NetLoggerFactoryAdapter(props, rt);

            props["ConfigTYPE"] = "external";
            a = new TestLog4NetLoggerFactoryAdapter(props, rt);

            props["ConfigTYPE"] = "any unknown";
            a = new TestLog4NetLoggerFactoryAdapter(props, rt);

            a.GetLogger("testLogger");

            mock.VerifyAll();
        }

        [Test]
        public void LogsCorrectLoggerName()
        {
            TestAppender testAppender = new TestAppender();
            BasicConfigurator.Configure(testAppender);

            Log4NetLoggerFactoryAdapter a;
            NameValueCollection props = new NameValueCollection();

            props["configType"] = "external";
            a = new Log4NetLoggerFactoryAdapter(props);

            a.GetLogger(this.GetType()).Debug("TestMessage");

            ClassicAssert.AreEqual(this.GetType().FullName, testAppender.LastLoggingEvent.GetLoggingEventData().LoggerName);
            ClassicAssert.AreEqual(this.GetType().FullName, testAppender.LastLoggingEvent.LocationInformation.ClassName);
            ClassicAssert.AreEqual(MethodBase.GetCurrentMethod().Name, testAppender.LastLoggingEvent.LocationInformation.MethodName);
            ClassicAssert.AreEqual("TestMessage", testAppender.LastLoggingEvent.MessageObject);
        }

        [Test]
        public void CachesLoggers()
        {
            NameValueCollection props = new NameValueCollection();

            props["configType"] = "external";
            Log4NetLoggerFactoryAdapter a = new Log4NetLoggerFactoryAdapter(props);

            ILog log = a.GetLogger(this.GetType());
            ClassicAssert.AreSame(log, a.GetLogger(this.GetType()));
        }

        [Test]
        public void CheckGlobalVariablesSet()
        {
            NameValueCollection props = new NameValueCollection();

            props["configType"] = "external";
            var a = new Log4NetLoggerFactoryAdapter(props);

            a.GetLogger(this.GetType()).GlobalVariablesContext.Set("TestKey", "TestValue");

            var actualValue = global::log4net.GlobalContext.Properties["TestKey"];

            ClassicAssert.AreEqual("TestValue", actualValue);
        }

        [Test]
        public void CheckThreadVariablesSet()
        {
            NameValueCollection props = new NameValueCollection();

            props["configType"] = "external";
            var a = new Log4NetLoggerFactoryAdapter(props);

            a.GetLogger(this.GetType()).ThreadVariablesContext.Set("TestKey", "TestValue");

            var actualValue = global::log4net.ThreadContext.Properties["TestKey"];

            ClassicAssert.AreEqual("TestValue", actualValue);
        }


		[Test]
		public void CheckNestedThreadVariablesSet()
		{
			NameValueCollection props = new NameValueCollection();
			props["configType"] = "external";
			var a = new Log4NetLoggerFactoryAdapter(props);

			bool hasItems = a.GetLogger(this.GetType()).NestedThreadVariablesContext.HasItems;
			ClassicAssert.AreEqual(false, hasItems);

			a.GetLogger(this.GetType()).NestedThreadVariablesContext.Push("TestValue1");
			a.GetLogger(this.GetType()).NestedThreadVariablesContext.Push("TestValue2");

			hasItems = a.GetLogger(this.GetType()).NestedThreadVariablesContext.HasItems;
			ClassicAssert.AreEqual(true, hasItems);

			int depth = global::log4net.NDC.Depth;
			ClassicAssert.AreEqual(2, depth);

			var actualValue = global::log4net.NDC.Pop();
			ClassicAssert.AreEqual("TestValue2", actualValue);

			actualValue = global::log4net.NDC.Pop();
			ClassicAssert.AreEqual("TestValue1", actualValue);

			hasItems = a.GetLogger(this.GetType()).NestedThreadVariablesContext.HasItems;
			ClassicAssert.AreEqual(false, hasItems);

			depth = global::log4net.NDC.Depth;
			ClassicAssert.AreEqual(0, depth);
		}

	}
}