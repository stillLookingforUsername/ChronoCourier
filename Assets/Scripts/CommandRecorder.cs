using System.Collections.Generic;
using UnityEngine;

public class CommandRecorder : MonoBehaviour
{
    public float recordDuration = 3f;
    public float tickRate = 30f;    //sample per second

    private Queue<Vector2> buffer = new Queue<Vector2>();
    private float tickTimer;
    private int maxSamples => Mathf.CeilToInt(recordDuration * tickRate);

    private void Update()
    {
        tickTimer += Time.unscaledDeltaTime;

        if (tickTimer >= 1f / tickRate)
        {
            tickTimer = 0f;
            //sample player input (ask PlayerController)
            var player = PlayerController.Instance;
            Vector2 sample = player ? player.GetInputVector() : Vector2.zero;
            buffer.Enqueue(sample);
            if (buffer.Count > maxSamples) buffer.Dequeue();
        }
    }

    //return a copy of the buffer as an array( olderst -> newest)
    public Vector2[] GetBuffer()
    {
        return buffer.ToArray();
    }

    //return reverse copy (newest -> oldest)
    public Vector2[] GetReversedBuffer()
    {
        var arr = GetBuffer();
        System.Array.Reverse(arr);
        return arr;
    }
}