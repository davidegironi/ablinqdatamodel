#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
#if NETFRAMEWORK
using DataContext = System.Data.Entity.DbContext;
#else
using DataContext = Microsoft.EntityFrameworkCore.DbContext;
#endif
using System.Linq;
using System.Linq.Expressions;

namespace AB.LinqData.Model
{
    public partial class GenericLinqDataRepository<T, M> : IGenericLinqDataRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// Check if any item exists using a predicate
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public bool Any(Expression<Func<T, bool>> predicate)
        {
            bool ret = false;
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                //count items
                if (predicate == null)
                    ret = context.GetTable<T>().Any();
                else
                    ret = context.GetTable<T>().Any(predicate);
            }
            return ret;
        }

        /// <summary>
        /// Check if any item exists
        /// </summary>
        /// <returns></returns>
        public bool Any()
        {
            return Any(null);
        }
    }
}
