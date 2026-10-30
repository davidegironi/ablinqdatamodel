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
        /// Count items using a predicate
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public long LongCount(Expression<Func<T, bool>> predicate)
        {
            long ret = 0;
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                //count items
                if (predicate == null)
                    ret = context.GetTable<T>().LongCount();
                else
                    ret = context.GetTable<T>().LongCount(predicate);
            }
            return ret;
        }

        /// <summary>
        /// Count all items 
        /// </summary>
        /// <returns></returns>
        public long LongCount()
        {
            return LongCount(null);
        }
    }
}
