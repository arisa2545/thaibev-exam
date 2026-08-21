namespace ExamApi.Exceptions;

/// <summary>ข้อมูลที่ client ส่งมาไม่ผ่าน business rule — Controller จะแปลงเป็น 400</summary>
public class ValidationException(string message) : Exception(message);
