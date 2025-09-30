using System;
using System.Collections.Generic;

public class Matriz
{
    public string key { get; set; }
    public string description { get; set; }
    public string value { get; set; }

}
public class Pp
{
    public IList<Matriz> matriz { get; set; }
    public string description { get; set; }
    public string total { get; set; }


}

public class Moa
{
    public IList<Matriz> matriz { get; set; }
    public string description { get; set; }
    public string total { get; set; }

}

public class Vl
{
    public IList<Matriz> matriz { get; set; }
    public string description { get; set; }


}

public class Rol
{
    public IList<Matriz> matriz { get; set; }
    public string description { get; set; }

}
public class Seccion
{
    public string key { get; set; }
    public string description { get; set; }
    public string value { get; set; }

}
public class Turno
{
    public string key { get; set; }
    public string description { get; set; }
    public string value { get; set; }

}
public class SystemOeeSecondaryPlantStandarModel
{
    public Pp pp { get; set; }
    public Moa moa { get; set; }
    public Vl vl { get; set; }
    public Rol rol { get; set; }
    public Seccion seccion { get; set; }
    public Turno turno { get; set; }
    public string uuid { get; set; }
    public string timeStamp { get; set; }

}