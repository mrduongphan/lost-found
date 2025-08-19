using System.Collections;
using System.Collections.Generic;
using Helper;
using UnityEngine;
using System;

public static class GameEvents
{
    public delegate void OnUpdateCoin();
    public static OnUpdateCoin onUpdateCoin;
    public static void OnSetCoin()
    {
        if (onUpdateCoin != null)
            onUpdateCoin();
    }

    public delegate void OnDragDone( );
    public static OnDragDone onMoveItem;
    public static void OnSetDragDone()
    {
        if (onMoveItem != null)
            onMoveItem();
    }
    
    public delegate void OnCusMoveIn( );
    public static OnCusMoveIn onMoveIn;
    public static void OnSetMoveIn()
    {
        if (onMoveIn != null)
            onMoveIn();
    }
}
