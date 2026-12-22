using System;

namespace YS.Knife.Query
{
    /// <summary>
    /// 标记该属性或字段不允许参与排序（orderBy）。
    /// 当使用 orderBy 构建排序表达式时，如果引用了被标记的成员，
    /// 将抛出 <see cref="Expressions.BuildException"/>。
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class IgnoreOrderByAttribute : Attribute
    {
    }
}
