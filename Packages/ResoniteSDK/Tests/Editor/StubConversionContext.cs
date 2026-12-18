using System;
using System.Reflection;

namespace ResoniteSDK.Tests
{
    // Every call returns the default value, so new interface members need no change here.
    public class StubConversionContext : DispatchProxy
    {
        public static IConversionContext Create() => Create<IConversionContext, StubConversionContext>();

        protected override object Invoke(MethodInfo targetMethod, object[] args)
        {
            var returnType = targetMethod.ReturnType;
            return returnType.IsValueType && returnType != typeof(void) ? Activator.CreateInstance(returnType) : null;
        }
    }
}
