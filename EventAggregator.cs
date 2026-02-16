using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP
{
    public class EventAggregator
    {
        /// <summary>
        /// static variable, stores a single instance of a class
        /// </summary>
        private static EventAggregator _instance;  
        /// <summary>
        /// Instance is a property that:
        /// If _instance is null → creates a new EventAggregator
        /// If already created → returns the existing one
        /// ??= is the "if null, then assign" operator
        /// </summary>
        public static EventAggregator Instance => _instance ??= new EventAggregator();
        /// <summary>
        /// Subscriber storage
        /// Dictionaey "key-value" 
        /// Type - the type of Event
        /// List<object> - the list subscribers at the this event
        /// </summary>
        private readonly Dictionary<Type, List<object>> _subscribes = new();

        public void Subscribe<T>(Action<T> action)
        {
            var evenType = typeof(T);
            if (!_subscribes.ContainsKey(evenType))
            {
                _subscribes[evenType] = new List<object>();

            }
            _subscribes[evenType].Add(action);
        }
        public void Publish<T>(T eventData)
        {
            var evenType = typeof (T);
            if (!_subscribes.ContainsKey(evenType)) return;
            foreach (var subscr in _subscribes[evenType])
            {
                ((Action<T>)subscr)(eventData);
            }
        }
    }
}
