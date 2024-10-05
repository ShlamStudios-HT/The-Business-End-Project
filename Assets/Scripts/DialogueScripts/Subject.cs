using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Subject", menuName = "Create new Subject")]
public class Subject : ScriptableObject
{
    public string SubjectName;
    public Sprite SubjectFace;
}
