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
        /// Get the first or default item using a predicate, order items
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="orderby"></param>
        /// <returns></returns>
        public T FirstOrDefault(Expression<Func<T, bool>> predicate, IGenericLinqDataOrder<T> orderby)
        {
            T ret = null;
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                IQueryable<T> dbQuery = context.GetTable<T>();

                //set the predicate
                if (predicate != null)
                    dbQuery = dbQuery.Where(predicate);

                if (orderby != null)
                {
                    //apply order
                    IOrderedQueryable<T> dbQueryOrdered = orderby.ApplyOrders(dbQuery);

                    ret = dbQueryOrdered.FirstOrDefault();
                }
                else
                {
                    ret = dbQuery.FirstOrDefault();
                }
            }
            return ret;
        }

        /// <summary>
        /// Get the first or default item using a predicate
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public T FirstOrDefault(Expression<Func<T, bool>> predicate)
        {
            return FirstOrDefault(predicate, null);
        }

        /// <summary>
        /// Get the first or default item, order items
        /// </summary>
        /// <param name="orderby"></param>
        /// <returns></returns>
        public T FirstOrDefault(IGenericLinqDataOrder<T> orderby)
        {
            return FirstOrDefault(null, orderby);
        }

        /// <summary>
        /// Get the first or default item
        /// </summary>
        /// <returns></returns>
        public T FirstOrDefault()
        {
            return FirstOrDefault(null, null);
        }
    }
}
