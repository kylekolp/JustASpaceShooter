using System;
using System.Collections.Generic;
using Godot;

public static class ComponentRetrieval
{
    //Returns a boolean whether at least 1 of the given type of node exists as a child
    public static bool HasChildComponentofType<T>(this Node2D node)
    {
        var childrenList = node.GetChildren();
        foreach(Node child in childrenList)
        {
            if(child is T)
            {
                return true;
            }
        }

        return false;
    }

    //Returns the first child component found of the given type
    public static T GetChildComponentFirst<T>(this Node2D node) where T : class
    {
        var childrenList = node.GetChildren();
        foreach(Node child in childrenList)
        {
            if(child is T)
            {
                return (T) Convert.ChangeType(child, typeof(T));
            }
        }

        return default(T);
    }

    //Returns a list of components of a given type. If no children of a type are found it returns an empty list.
    public static List<T> GetChildrenComponents<T>(this Node2D node) where T : IComparable
    {
        List<T> resultList = new List<T>();

        var childrenList = node.GetChildren();
        foreach(Node child in childrenList)
        {
            if(child is T)
            {
                resultList.Add((T) Convert.ChangeType(child, typeof(T)));
            }
        }

        return resultList;
    }
    
}