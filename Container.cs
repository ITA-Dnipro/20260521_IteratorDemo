using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260521_IteratorDemo
{
    public struct Container: IEnumerable<int>
    {
        private int[] _data;

        public Container(params int[] data)
        {
            _data = data;
        }

        /*public*/ IEnumerator IEnumerable.GetEnumerator()
        {
            return new ContainerIterator(this);
        }

        IEnumerator<int> IEnumerable<int>.GetEnumerator()
        {
            return new ContainerIterator(this);
        }

        private struct ContainerIterator : IEnumerator, IEnumerator<int>
        {
            private Container _source;
            private int _index;

            public ContainerIterator(Container source)
            {
                _source = source;
                _index = -1;
            }

            public object Current => _source._data[_index];

            int IEnumerator<int>.Current => _source._data[_index];

            public void Dispose()
            {
            }

            public bool MoveNext()
            {
                _index++;

                return _index < _source._data.Length;
            }

            public void Reset()
            {
                _index = -1;
            }
        }
    }
}
