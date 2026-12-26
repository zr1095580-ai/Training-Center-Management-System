namespace TrainingCenter.Api;
public class Course { public int Id {get;set;}
public string Title {get;set;} = string.Empty;
public string Description {get;set;} = string.Empty;
public int Capacity {get;set;}
public DateTime StartDate {get;set;}
public DateTime EndDate {get;set;}
public int? InstructorId {get;set;}
}
