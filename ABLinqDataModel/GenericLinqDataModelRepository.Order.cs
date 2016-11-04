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
        public IGenericLinqDataOrder<T> OrderBy<TKey>(Expression<Func<T, TKey>> selector)
        {
            return new GenericLinqDataOrder<T, TKey>(this, selector, true);
        }

        /// <summary>
        /// OrderBy in descending direction using a selector
        /// </summary>
        /// <returns></returns>
        public IGenericLinqDataOrder<T> OrderByDescending<TKey>(Expression<Func<T, TKey>> selector)
        {
            return new GenericLinqDataOrder<T, TKey>(this, selector, false);
        }
    }
}
