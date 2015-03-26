using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AB.LinqData.Model
{
    public class GenericLinqDataRepository<T, M> : IGenericLinqDataRepository<T, M>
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
        /// Get Entites from the context, using a predicate, eventually load related object using navigationProperties
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="navigationProperties"></param>
        /// <returns></returns>
        public virtual IList<T> List(Func<T, bool> predicate, params Expression<Func<T, object>>[] navigationProperties)
        {
            List<T> list = new List<T>();
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                //get items
                if (predicate == null)
                    list = context.GetTable<T>()
                        .ToList<T>();
                else
                    list = context.GetTable<T>()
                        .Where(predicate) //apply where clause
                        .ToList<T>();
            }
            return list;
        }

        /// <summary>
        /// Get All Entites from the context, using a predicate, eventually load related object using navigationProperties
        /// </summary>
        /// <param name="navigationProperties"></param>
        /// <returns></returns>
        public IList<T> List(params Expression<Func<T, object>>[] navigationProperties)
        {
            return List(null, navigationProperties);
        }

        /// <summary>
        /// Add entity to context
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
        /// Add entity to context, do check actions, never throw exceptions, if any raised build the exception string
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

        /// <summary>
        /// Update context entity
        /// </summary>
        /// <param name="item"></param>
        public virtual void Update(T item)
        {
            //udpate item
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                var oldItem = context.GetTable<T>().Where(s => s == item).SingleOrDefault(); //find previous item
                using (var context2 = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
                {
                    item.GetType().GetConstructor(Type.EmptyTypes).Invoke(item, null); //detach item
                    context2.GetTable<T>().Attach(item, oldItem);
                    context2.SubmitChanges();
                }
            }

        }

        /// <summary>
        /// Update context entity, do check actions, never throw exceptions, if any raised build the exception string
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

        /// <summary>
        /// Remove entity from context
        /// </summary>
        /// <param name="item"></param>
        public virtual void Remove(T item)
        {
            //remove items
            using (var context = (DataContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                var oldItem = context.GetTable<T>().Where(s => s == item).SingleOrDefault(); //find previous item

                context.GetTable<T>().DeleteOnSubmit(oldItem);
                context.SubmitChanges();
            }
        }

        /// <summary>
        /// Remove entity from context, do check actions, never throw exceptions, if any raised build the exception string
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
        /// Check if entity can be Added, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public virtual bool CanAdd(ref string[] errors, T item)
        {
            bool ret = true;
            errors = new string[] { };

            return ret;
        }

        /// <summary>
        /// Check if entity can be Added
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanAdd(T item)
        {
            string[] errors = new string[] { };
            return CanAdd(ref errors, item);
        }

        /// <summary>
        /// Check if entity can be Updated, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public virtual bool CanUpdate(ref string[] errors, T item)
        {
            bool ret = true;
            errors = new string[] { };

            return ret;
        }

        /// <summary>
        /// Check if entity can be Updated
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanUpdate(T item)
        {
            string[] errors = new string[] { };
            return CanUpdate(ref errors, item);
        }

        /// <summary>
        /// Check if entity can be Removed, return error messages
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public virtual bool CanRemove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, T item)
        {
            bool ret = true;
            errors = new string[] { };

            return ret;
        }

        /// <summary>
        /// Check if entity can be Removed, return error messages
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanRemove(bool checkForeingKeys, ref string[] errors, T item)
        {
            return CanRemove(checkForeingKeys, null, ref errors, item);
        }

        /// <summary>
        /// Check if entity can be Removed
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanRemove(bool checkForeingKeys, T item)
        {
            string[] errors = new string[] { };
            return CanRemove(checkForeingKeys, ref errors, item);
        }

        /// <summary>
        /// Check if entity can be Removed, check ForeingKeys constraints, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanRemove(ref string[] errors, T item)
        {
            return CanRemove(true, ref errors, item);
        }

        /// <summary>
        /// Check if entity can be Removed
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanRemove(T item)
        {
            string[] errors = new string[] { };
            return CanRemove(true, ref errors, item);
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
}
