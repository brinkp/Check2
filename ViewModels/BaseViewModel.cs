using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Check.ViewModels
{
    internal class BaseViewModel : INotifyPropertyChanged
    {
        #region Delegates and events

        public event PropertyChangedEventHandler PropertyChanged;

        //[NotifyPropertyChangedInvocator]
        public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            catch
            {
                // Do nothing
            }
        }

        #endregion

        #region ByteArrayComparer

        public class ByteArrayComparer : IEqualityComparer<byte[]>
        {
            public bool Equals(byte[] x, byte[] y)
            {
                if (x is null || y is null) return false;

                int lengthX  = x.Length;
                int lengthY  = y.Length;

                if (lengthX != lengthY)     return false;

                if (ReferenceEquals(x, y))  return true ;

                return x.AsSpan().SequenceEqual(y.AsSpan());
            }

            public int GetHashCode(byte[] bytes)
            {
                //HashCode hash = new HashCode();

                //hash.Add(obj);

                //return hash.ToHashCode();

                //if (obj is null) return 0;

                unchecked
                {
                    int hash = 17;

                    foreach (byte b in bytes)
                    {
                        hash = hash * 31 + b;
                    }

                    return hash;
                }
            }
        }

        #endregion
    }
}
