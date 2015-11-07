#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq.Expressions;

namespace AB.LinqData.Model
{
    public partial class GenericLinqDataRepository<T, M> : IGenericLinqDataRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// OrderBy in ascending direction using a selector
        /// </summary>
        /// <returns></returns>
        public IGenericLinqDataOrder<T> OrderBy(Expression<Func<T, object>> selector)
        {
            return new GenericLinqDataOrder<T>(this, selector, GenericLinqDataOrder<T>.Sort.Ascending);
        }

        /// <summary>
        /// OrderBy in descending direction using a selector
        /// </summary>
        /// <returns></returns>
        public IGenericLinqDataOrder<T> OrderByDescending(Expression<Func<T, object>> selector)
        {
            return new GenericLinqDataOrder<T>(this, selector, GenericLinqDataOrder<T>.Sort.Descending);
        }
    }
}
