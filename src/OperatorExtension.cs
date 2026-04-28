
using System;
using System.ComponentModel;

namespace RestartOverdose;

[Description("运算符Extension太好玩了有没有懂的")]
public static class OperatorExtension
{
    extension<T>(T)
    {
        public static T operator >>(T source, Action<T> action)
        {
            action(source);
            return source;
        }

        public static T operator <<(T _, T source2)
        {
            return source2;
        }
    }
}