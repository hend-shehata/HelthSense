namespace HealthSense.DTOs;

public record SendMonitorRequestDto(
    string MonitorCode,
    string? RelationshipType,
    bool LivesWithPatient = false
);

public record RespondMonitoringRequestDto(
    bool Accept
);

public record IncomingMonitoringRequestDto(
    Guid Id,
    Guid MonitorId,
    string MonitorCode,
    string MonitorName,
    string? RelationshipType,
    bool LivesWithPatient,
    string Status,
    DateTime RequestedAt,
    DateTime? ExpiresAt
);

public record MonitorRelationshipItemDto(
    Guid Id,
    Guid PatientId,
    string PatientCode,
    string PatientName,
    string? RelationshipType,
    bool LivesWithPatient,
    string Status,
    DateTime RequestedAt,
    DateTime? ExpiresAt
);

public record LinkedPatientDto(
    Guid RelationshipId,
    Guid PatientId,
    string PatientCode,
    string PatientName,
    string? RelationshipType,
    bool LivesWithPatient,
    DateTime? LinkedAt
);