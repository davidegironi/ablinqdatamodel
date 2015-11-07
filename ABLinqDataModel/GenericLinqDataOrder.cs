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
    public class GenericLinqDataOrder<T> : IGenericLinqDataOrder<T>
        where T : class
    {
        /// <summary>
        /// Sorting directions
        /// </summary>
        public enum Sort { Ascending, Descending };

        /// <summary>
        /// Sorting direction
        /// </summary>
        public Sort Direction { get; private set; }

        /// <summary>
        /// Entity selector
        /// </summary>
        public Expression<Func<T, object>> Selector { get; private set; }

        /// <summary>
        /// Caller
        /// </summary>
        private object _caller = null;

        /// <summary>
        /// Order constructor
        /// </summary>
        /// <param name="caller"></param>
        public GenericLinqDataOrder(object caller)
        {
            _caller = caller;
            Direction = Sort.Ascending;
            Selector = null;
        }

        /// <summary>
        /// Order constructor that sets the direction and the selector
        /// </summary>
        /// <param name="caller"></param>
        /// <param name="selector"></param>
        /// <param name="direction"></param>
        public GenericLinqDataOrder(object caller, Expression<Func<T, object>> selector, Sort direction)
        {
            _caller = caller;
            Direction = direction;
            Selector = selector;
        }

        /// <summary>
        /// Get the parent GenericLinqDataOrder
        /// </summary>
        public GenericLinqDataOrder<T> Parent
        {
            get
            {
                if (_caller.GetType() == typeof(GenericLinqDataOrder<T>))
                    return (GenericLinqDataOrder<T>)_caller;
                else
                    return null;
            }
        }

        /// <summary>
        /// Check if has a GenericLinqDataOrder parent
        /// </summary>
        /// <returns></returns>
        public bool HasParent()
        {
            if (_caller.GetType() != typeof(GenericLinqDataOrder<T>))
                return false;
            return true;
        }

        /// <summary>
        /// Ascending order
        /// </summary>
        /// <param name="selector"></param>
        /// <returns></returns>
        public IGenericLinqDataOrder<T> ThenBy(Expression<Func<T, object>> selector)
        {
            return new GenericLinqDataOrder<T>(this, selector, GenericLinqDataOrder<T>.Sort.Ascending);
        }

        /// <summary>
        /// Descending order
        /// </summary>
        /// <param name="selector"></param>
        /// <returns></returns>
        public IGenericLinqDataOrder<T> ThenByDescending(Expression<Func<T, object>> selector)
        {
            return new GenericLinqDataOrder<T>(this, selector, GenericLinqDataOrder<T>.Sort.Descending);
        }

        /// <summary>
        /// Build the reversed array that can be used to evaluate ordered selectors
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static GenericLinqDataOrder<T>[] ToArray(GenericLinqDataOrder<T> order)
        {
            GenericLinqDataOrder<T>[] ret = new GenericLinqDataOrder<T>[] { };
            GenericLinqDataOrder<T> currentOrder = order;
            while (currentOrder != null)
            {
                ret = ret.Concat(new GenericLinqDataOrder<T>[] { new GenericLinqDataOrder<T>(null, currentOrder.Selector, currentOrder.Direction) }).ToArray();
                if (currentOrder.HasParent())
                    currentOrder = currentOrder.Parent;
                else
                    currentOrder = null;
            }
            return ret.Reverse().ToArray();
        }
    }
}
