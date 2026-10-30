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

namespace AB.LinqData.Model
{
    public partial class GenericLinqDataRepository<T, M> : IGenericLinqDataRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// Add an item
        /// </summary>
        /// <param name="item"></param>
        public virtual void Add(T item)
        {
            //add item
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                context.GetTable<T>().InsertOnSubmit(item);
                context.SubmitChanges();
            }
        }

        /// <summary>
        /// Add an item, do check actions, return error messages, if any exception raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Add(ref string[] errors, ref string exceptionTrace, T item)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be added
                if (CanAdd(ref errors, item))
                {
                    try
                    {
                        //try to add item
                        Add(item);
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
