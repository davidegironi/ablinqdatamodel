#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq;
using System.Linq.Expressions;

namespace AB.LinqData.Model
{
    public interface IGenericLinqDataOrder<T>
        where T : class
    {
        bool SortAscending { get; set; }
        IGenericLinqDataOrder<T> GetParent();
        IGenericLinqDataOrder<T> ThenBy<TKey>(Expression<Func<T, TKey>> selector);
        IGenericLinqDataOrder<T> ThenByDescending<TKey>(Expression<Func<T, TKey>> selector);
        IOrderedQueryable<T> ApplyOrders(IQueryable<T> query);
        IOrderedQueryable<T> ApplyOrderByAscending(IQueryable<T> query);
        IOrderedQueryable<T> ApplyOrderByDescending(IQueryable<T> query);
        IOrderedQueryable<T> ApplyThenByAscending(IOrderedQueryable<T> queryOrdered);
        IOrderedQueryable<T> ApplyThenByDescending(IOrderedQueryable<T> queryOrdered);
    }
}
