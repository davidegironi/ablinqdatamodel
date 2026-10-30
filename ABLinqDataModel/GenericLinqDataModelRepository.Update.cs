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
        /// Update an item
        /// </summary>
        /// <param name="item"></param>
        public virtual void Update(T item)
        {
            //update item
#if NETFRAMEWORK
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                context.Entry(item).State = System.Data.Entity.EntityState.Modified;
                context.SubmitChanges();
            }
#else
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                var oldItem = context.GetTable<T>().Where(s => s == item).SingleOrDefault();
                using (var context2 = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
                {
                    item.GetType().GetConstructor(Type.EmptyTypes).Invoke(item, null);
                    context2.GetTable<T>().Attach(item, oldItem);
                    context2.SubmitChanges();
                }
            }
#endif

        }

        /// <summary>
        /// Update an item, do check actions, return error messages, if any exception raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Update(ref string[] errors, ref string exceptionTrace, T item)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be updated
                if (CanUpdate(ref errors, item))
                {
                    try
                    {
                        //try to update item
                        Update(item);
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
    }
}
