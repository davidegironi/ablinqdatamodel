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

namespace AB.LinqData.Model
{
    public partial class GenericLinqDataRepository<T, M> : IGenericLinqDataRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// Remove an item
        /// </summary>
        /// <param name="item"></param>
        public virtual void Remove(T item)
        {
            //remove items
#if NETFRAMEWORK
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                context.Entry(item).State = System.Data.Entity.EntityState.Deleted;
                context.SubmitChanges();
            }
#else
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                var oldItem = context.GetTable<T>().Where(s => s == item).SingleOrDefault();
                context.GetTable<T>().DeleteOnSubmit(oldItem);
                context.SubmitChanges();
            }
#endif
        }

        /// <summary>
        /// Remove items
        /// </summary>
        /// <param name="items"></param>
        public void Remove(T[] items)
        {
            foreach (T item in items)
            {
                Remove(item);
            }
        }

        /// <summary>
        /// Remove an item, do check actions, return error messages, if any exception raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Remove(ref string[] errors, ref string exceptionTrace, T item)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be removed
                if (CanRemove(ref errors, item))
                {
                    try
                    {
                        //try to remove item
                        Remove(item);
                        ret = true;
                    }
                    catch (Exception ex)
                    {
                        //detach item if errors happens
                        using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
                        {
                            item.GetType().GetConstructor(Type.EmptyTypes).Invoke(item, null); //detach item
                        }

                        //build string for exception raised during context commit
                        try
                        {
                            GetExceptionString(ref exceptionTrace, 0, ex);
                        }
                        catch
                        {
                            exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //build string for exception raised during check actions
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Remove items, do check actions, return error messages, if any exception raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool Remove(ref string[] errors, ref string exceptionTrace, T[] items)
        {
            bool ret = false;

            foreach (T item in items)
            {
                ret = Remove(ref errors, ref exceptionTrace, item);
                if (!ret)
                    break;
            }

            return ret;
        }

    }
}
