namespace ExamApi.Exceptions;

/// <summary>ไม่พบข้อมูลที่ client ต้องการ — Controller จะแปลงเป็น 404</summary>
public class NotFoundException(string message) : Exception(message);
