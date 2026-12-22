using System;

namespace YS.Knife.Query
{
    /// <summary>
    /// 标记该属性或字段不允许参与过滤（filter）条件。
    /// 当使用 <see cref="Builder.CreateFilter{T}(System.Linq.Expressions.Expression{Func{T, bool}})"/> 构建过滤条件时，
    /// 如果引用了被标记的成员，将抛出 <see cref="Expressions.BuildException"/>。
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class IgnoreFilterAttribute : Attribute
    {
    }
}
