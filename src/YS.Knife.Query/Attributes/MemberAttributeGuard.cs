using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using YS.Knife.Query.Expressions;

namespace YS.Knife.Query
{
    /// <summary>
    /// 校验成员是否允许参与 filter / orderBy 构建。
    /// </summary>
    internal static class MemberAttributeGuard
    {
        /// <summary>
        /// 校验成员未被标记 <see cref="IgnoreFilterAttribute"/>，否则抛出 <see cref="BuildException"/>。
        /// </summary>
        public static void EnsureFilterAllowed(MemberInfo member)
        {
            if (member == null)
            {
                return;
            }
            if (member.GetCustomAttribute<IgnoreFilterAttribute>(true) != null)
            {
                throw new BuildException(
                    $"The member '{member.DeclaringType?.FullName}.{member.Name}' can not be used in filter because it is marked with [{nameof(IgnoreFilterAttribute)}].");
            }
        }

        /// <summary>
        /// 校验属性路径上的所有成员均未被标记 <see cref="IgnoreOrderByAttribute"/>，否则抛出 <see cref="BuildException"/>。
        /// </summary>
        public static void EnsureOrderByAllowed(Type rootType, List<ValuePath> paths)
        {
            var currentType = rootType;
            foreach (var path in (paths ?? new List<ValuePath>()).TrimNotNull())
            {
                if (currentType == null || path.IsConstant || path.IsFunction)
                {
                    return;
                }
                var property = PropertyFinder.TryGetProertyOrField(currentType, path.Name);
                if (property == null)
                {
                    // 找不到成员时交给后续逻辑抛出原有错误信息
                    return;
                }
                if (property.GetCustomAttribute<IgnoreOrderByAttribute>(true) != null)
                {
                    throw new BuildException(
                        $"The member '{currentType.FullName}.{property.Name}' can not be used in orderBy because it is marked with [{nameof(IgnoreOrderByAttribute)}].");
                }
                currentType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            }
        }
    }
}
