using System;
using System.Collections.Generic;

namespace NDRBT
{
    public enum ENodeState
    {
        RUNNING,
        SUCCESS,
        FAILURE
    }

    public class Node
    {
        protected ENodeState state;
        public Node Parent { get; set; }
        protected List<Node> children = new List<Node>();

        public Dictionary<string, object> dataContext
         = new Dictionary<string, object>();

        public Node()
        {
            Parent = null;
        }

        public Node(List<Node> children)
        {
            if (children == null) throw new ArgumentNullException(nameof(children));
            foreach (Node child in children)
                Attach(child);
        }

        public void Attach(Node node)
        {
            if (node == null) throw new ArgumentNullException(nameof(node));
            if (node.Parent != null) throw new InvalidOperationException("Node already belongs to a parent.");
            for (Node ancestor = this; ancestor != null; ancestor = ancestor.Parent)
                if (ancestor == node) throw new InvalidOperationException("Cannot attach an ancestor.");
            node.Parent = this;
            children.Add(node);
        }

        public virtual ENodeState Evaluate() => ENodeState.FAILURE;

        public void SetData(string key, object value)
        {
            dataContext[key] = value;
        }

        public object GetData(string key)
        {
            for (Node node = this; node != null; node = node.Parent)
                if (node.dataContext.TryGetValue(key, out object value))
                    return value;
            return null;
        }

        public bool ClearData(string key)
        {
            for (Node node = this; node != null; node = node.Parent)
                if (node.dataContext.Remove(key))
                    return true;
            return false;
        }
    }
}