using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Moq;
using Xunit.Sdk;

namespace EQXMedia.TxFileSystem.Tests.Attributes
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public abstract class MockingFactAttribute : BeforeAfterTestAttribute
    {
        public static readonly object MocksLock = new object();

        protected MockingFactAttribute([CallerMemberName] string unitTestMethodName = "") : base()
        {
            UnitTestMethodName = unitTestMethodName;

            lock (MocksLock)
            {
                if (Mocks == default)
                {
                    Mocks = new Dictionary<string, IList<Mock>>();
                }
            }
        }

        public static Dictionary<string, IList<Mock>> Mocks { get; set; }

        public string UnitTestMethodName { get; private set; }

        public override void After(MethodInfo methodUnderTest)
        {
            CleanMocks();

            base.After(methodUnderTest);
        }

        protected void AddMock(Mock mock)
        {
            lock (MocksLock)
            {
                if (!Mocks.TryGetValue(UnitTestMethodName, out IList<Mock> mocks))
                {
                    mocks = new List<Mock>();
                    Mocks.Add(UnitTestMethodName, mocks);
                }

                mocks.Add(mock);
            }
        }

        internal void CleanMocks()
        {
            lock (MocksLock)
            {
                if (Mocks.ContainsKey(UnitTestMethodName))
                {
                    Mocks.Remove(UnitTestMethodName);
                }
            }
        }

        public Mock<TMock> GetMock<TMock>() where TMock : class
        {
            lock (MocksLock)
            {
                var mock = Mocks[UnitTestMethodName]
                    .First(m => m.GetType() == typeof(Mock<TMock>) || m.Object.GetType().GetInterfaces().Contains(typeof(TMock)));

                return mock as Mock<TMock>;
            }
        }

        protected dynamic GetMock(Type mockedType)
        {
            lock (MocksLock)
            {
                if (!mockedType.Assembly.FullName.Contains("Moq"))
                {
                    mockedType = typeof(Mock<>).MakeGenericType(mockedType);
                    var found = Mocks[UnitTestMethodName]
                        .FirstOrDefault(m => m.GetType() == mockedType || m.Object.GetType().GetInterfaces().Contains(mockedType));

                    return found as dynamic;
                }

                var mock = Mocks[UnitTestMethodName]
                    .FirstOrDefault(m =>
                    {
                        var t1 = m.Object.GetType().AssemblyQualifiedName;
                        var t2 = mockedType.GenericTypeArguments[0].AssemblyQualifiedName;

                        return t1.Equals(t2);
                    });

                return mock as dynamic;
            }
        }
    }
}
