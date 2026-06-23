/*
 * Class containing  static helper functions
 */
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class StaticFunctions
{
    public static int Modulo(int a, int b)
    {
        return (a % b + b) % b;
    }


    // Converts a number between 0 and 1 as defined raw percentage to decibel numbers.
    public static float ConvertPercentageRawToDecibels(float percentValue)
    {
        if (percentValue == 0)
        {
            return GameConstants.MUTE_IN_DB;
        }
        return Mathf.Clamp(Mathf.Log10(percentValue) * 20, 
                           GameConstants.MUTE_IN_DB, 
                           GameConstants.MAX_VOLUME_IN_DB);
    }

    public static void ToggleTextYesNo(TextMeshProUGUI textField, bool value)
    {
        if (value)
        {
            textField.text = "YES";
        }
        else
        {
            textField.text = "NO";
        }
    }
    public static void ClearTextField(TextMeshProUGUI textField)
    {
        textField.text = "";
    }

    // Vector functions:
    // Find the unit vector of a 2D vector
    public static Vector2 UnitVector(Vector2 vector)
    {
        float[] unitVectorArray = UnitVector(vector.x, vector.y);
        return new Vector2(unitVectorArray[0], unitVectorArray[1]);
    }
    // Find the magnitude of a 2D vector
    public static float VectorMagnitude(Vector2 vector)
    {
        return VectorMagnitude(vector.x, vector.y);
    }

    // Do scalar multiplication on some vector vectorArray by value scalar
    public static float[] ScalarMultiplication(float scalar, params float[] vectorArray)
    {
        float[] scaledVector = new float[vectorArray.Length];
        for (int i = 0; i < vectorArray.Length; i++)
        {
            scaledVector[i] = scalar * vectorArray[i];
        }
        return scaledVector;
    }
    // Find the unit vector of VectorArray
    public static float[] UnitVector(params float[] vectorArray)
    {
        float magnitude = VectorMagnitude(vectorArray);
        magnitude = 1 / magnitude;

        return ScalarMultiplication(magnitude, vectorArray);
    }
    // Scale the ND vector given as list of components or as 
    // array such that direction is preserved but magnitude is scaled to that of targetMagnitude
    public static float[] ScaleVectorMagnitude(float targetMagnitude, params float[] currentVectorArray)
    {
        //find unit vector of current velocity
        float[] newVelocityVectorArray = UnitVector(currentVectorArray);
        //scale unit vector to the target magnitude
        newVelocityVectorArray = ScalarMultiplication(targetMagnitude, newVelocityVectorArray);

        return newVelocityVectorArray;
    }
    // Compute the magnitude of the vector given its components in array form or as list of params i, j, k, ...
    public static float VectorMagnitude(params float[] vectorArray)
    {
        float squaredCompSum = 0;
        for (int i = 0; i < vectorArray.Length; i++)
        {
            squaredCompSum += (vectorArray[i] * vectorArray[i]);
        }
        return (float)System.Math.Sqrt(squaredCompSum);
    }


    // Random number generator:
    // Return some random double value between min and max such that min is inclusive and max is exclusive
    public static double RandomRealNumber(double min, double max)
    {
        return StaticObjects.RANDOM.NextDouble() * (max - min) + min;
    }


    /* Modify currentResourceValue by modifyValue such that currentResourceValue = max[0, (currentResourceValue + modifyValue)].
     * Optional maxResourceValue tag : if given then currentResourceValue = max[0, min[(currentResourceValue + modifyValue), maxResourceValue]]. 
     * Return the new resource value: newResourceValue */
    public static float ModifyResourceValue(float currentResourceValue, float modifyValue, float maxResourceValue = 0)
    {
        if (modifyValue == 0)
        {
            return currentResourceValue;
        }

        float newResourceValue = currentResourceValue + modifyValue;
        if (newResourceValue < 0)
        {
            return 0;
        }
        if (maxResourceValue == 0)
        {
            return newResourceValue;
        }
        switch ((maxResourceValue - newResourceValue) < 0)
        {
            case false: // newResourceValue less than or equal to maxResourceValue
                return newResourceValue;
            default: // newResourceValue more than maxResourceValue
                return maxResourceValue;
        }
    }
}
