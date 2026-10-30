#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
#if NETFRAMEWORK
using System.Data.Entity;
#else
using Microsoft.EntityFrameworkCore;
#endif
#if !NETFRAMEWORK
using Microsoft.EntityFrameworkCore.ChangeTracking;
#endif

namespace AB.LinqData.Model
{
    public partial class GenericLinqDataRepository<T, M> : IGenericLinqDataRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// Get or Set context Type
        /// </summary>
        protected internal Type ContextType { get; private set; }

        /// <summary>
        /// Get or Set context creation parameters
        /// </summary>
        protected internal object[] ContextParameters { get; private set; }

        /// <summary>
        /// Get or Set caller of this class
        /// </summary>
        protected internal M BaseModel { get; private set; }

        /// <summary>
        /// Exception String Builder max depth
        /// </summary>
        private const int ExceptionStringBuilderMaxDepth = 10;

        /// <summary>
        /// Instantiate the data repository, you must call the Initialize method
        /// </summary>
        public GenericLinqDataRepository()
        { }

        /// <summary>
        /// Initialize the repository
        /// </summary>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="baseModel"></param>
        public void Initialize(Type contextType, object[] contextParameters, object baseModel)
        {
            ContextType = contextType;
            ContextParameters = contextParameters;
            BaseModel = baseModel as M;
        }

        /// <summary>
        /// Build the Exception string
        /// </summary>
        /// <param name="s"></param>
        /// <param name="depth"></param>
        /// <param name="ex"></param>
        protected void GetExceptionString(ref string s, int depth, Exception ex)
        {
            if (ex == null)
            {
                s += "EXCEPTIONERR   : No Exception found." + Environment.NewLine;
            }
            else
            {
                if (depth < ExceptionStringBuilderMaxDepth)
                {
                    if (depth > 0)
                    {
                        s += "INNEREXCEPTION   " + depth + Environment.NewLine;
                    }
                    s += "MESSAGE        : " + ex.Message + Environment.NewLine;
                    s += "SOURCE         : " + ex.Source + Environment.NewLine;
                    s += "TARGETSITE     : " + ex.TargetSite + Environment.NewLine;
                    s += "STACKTRACE     : " + Environment.NewLine + ex.StackTrace.ToString() + Environment.NewLine;
                    if (ex.InnerException != null)
                    {
                        s += "-------------------------------------------------------" + Environment.NewLine;
                        s += Environment.NewLine;
                        depth++;
                        try
                        {
                            GetExceptionString(ref s, depth, ex.InnerException);
                        }
                        catch
                        {
                            s += "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }

                }
            }
        }
    }

    internal static class GenericLinqDataRepositoryEFExtensions
    {
        /// <summary>
        /// Gets the entity set for the specified context
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <returns></returns>
        public static DbSet<T> GetTable<T>(this DbContext context)
            where T : class
        {
            return context.Set<T>();
        }

        /// <summary>
        /// Marks an entity for insertion when changes are submitted
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="table"></param>
        /// <param name="item"></param>
        public static void InsertOnSubmit<T>(this DbSet<T> table, T item)
            where T : class
        {
            table.Add(item);
        }

        /// <summary>
        /// Marks an entity for deletion when changes are submitted
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="table"></param>
        /// <param name="item"></param>
        public static void DeleteOnSubmit<T>(this DbSet<T> table, T item)
            where T : class
        {
            table.Remove(item);
        }

#if !NETFRAMEWORK
        /// <summary>
        /// Attaches an entity and sets its original values for change tracking
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="table"></param>
        /// <param name="item"></param>
        /// <param name="original"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public static EntityEntry<T> Attach<T>(this DbSet<T> table, T item, T original)
            where T : class
        {
            if (original == null)
            {
                throw new InvalidOperationException("The entity to update could not be found.");
            }

            var entry = table.Attach(item);
            entry.OriginalValues.SetValues(original);
            return entry;
        }
#endif

        /// <summary>
        /// Persists pending changes in the context
        /// </summary>
        /// <param name="context"></param>
        public static void SubmitChanges(this DbContext context)
        {
            context.SaveChanges();
        }
    }
}
