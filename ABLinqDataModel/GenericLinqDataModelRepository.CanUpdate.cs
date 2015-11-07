#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.LinqData.Model
{
    public partial class GenericLinqDataRepository<T, M> : IGenericLinqDataRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// Check if an item can be update, return error messages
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
        /// Check if an item can be updated
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanUpdate(T item)
        {
            string[] errors = new string[] { };
            return CanUpdate(ref errors, item);
        }
    }
}
