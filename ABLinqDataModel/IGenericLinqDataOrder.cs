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
    public interface IGenericLinqDataOrder<T>
        where T : class
    {
        IGenericLinqDataOrder<T> ThenBy(Expression<Func<T, object>> selector);
        IGenericLinqDataOrder<T> ThenByDescending(Expression<Func<T, object>> selector);
    }
}
