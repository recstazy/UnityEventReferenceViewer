using System.Collections.Generic;
using UnityEngine;
using System.Reflection;
using UnityEngine.Events;
using System.Linq;

namespace UnityEventReferenceViewer
{
    public class EventReferenceInfo
    {
        public MonoBehaviour Owner { get; set; }
        public List<MonoBehaviour> Listeners { get; set; } = new List<MonoBehaviour>();
        public List<string> MethodNames { get; set; } = new List<string>();
    }

    public class UnityEventReferenceFinder : MonoBehaviour
    {
        #region Fields

        #endregion

        #region Properties

        #endregion

        [ContextMenu("FindReferences")]
        public void FindReferences()
        {
            FindAllUnityEventsReferences();
        }

        public static List<EventReferenceInfo> FindAllUnityEventsReferences()
        {
            var behaviours = Resources.FindObjectsOfTypeAll<MonoBehaviour>();
            var componentsAndEvents = new Dictionary<MonoBehaviour, List<UnityEventBase>>();

            foreach (var b in behaviours)
            {
                var info = b.GetType().GetTypeInfo();
                var evnts = info.DeclaredFields.Where(f => f.FieldType.IsSubclassOf(typeof(UnityEventBase))).ToList();

                List<UnityEventBase> eventBases = new List<UnityEventBase>();
                foreach (var e in evnts)
                {
                    eventBases.Add(e.GetValue(b) as UnityEventBase);
                }

                if (eventBases.Count != 0)
                {
                    componentsAndEvents.Add(b, eventBases);
                }
            }

            var infos = new List<EventReferenceInfo>();

            foreach (var component in componentsAndEvents)
            {
                foreach (var e in component.Value)
                {
                    int count = e.GetPersistentEventCount();
                    var info = new EventReferenceInfo();
                    info.Owner = component.Key;

                    for (int i = 0; i < count; i++)
                    {
                        var obj = e.GetPersistentTarget(i);
                        var method = e.GetPersistentMethodName(i);

                        info.Listeners.Add(obj as MonoBehaviour);
                        info.MethodNames.Add(obj.GetType().Name.ToString() + "." + method);
                    }

                    infos.Add(info);
                }
            }

            return infos;
        }
    }
}