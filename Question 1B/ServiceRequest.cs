using EmfuleniMunicipality;
using System;
using System.Collections.Generic;
using System.Text;

    namespace EmfuleniMunicipality
    {
        
        // Captures details about a utility-related service request.
        
        public class ServiceRequest
        {
            private static int _idCounter = 1;

            public int RequestId { get; }
            public string RequestType { get; set; }
            public int PriorityLevel { get; set; }   // 1 (low) – 5 (critical)
            public int SeverityLevel { get; set; }   // 1 (minor) – 10 (extreme)
            public double EstimatedResolutionHours { get; set; }
            public Resident AssignedResident { get; set; }
            public bool IsProcessed { get; set; }

            public ServiceRequest(string requestType, int priorityLevel, int severityLevel,
                                  double estimatedResolutionHours, Resident assignedResident)
            {
                RequestId = _idCounter++;
                RequestType = requestType;
                PriorityLevel = priorityLevel;
                SeverityLevel = severityLevel;
                EstimatedResolutionHours = estimatedResolutionHours;
                AssignedResident = assignedResident;
                IsProcessed = false;
            }

            public override string ToString()
            {
                return $"  Request ID      : {RequestId}\n" +
                       $"  Request Type    : {RequestType}\n" +
                       $"  Priority Level  : {PriorityLevel}/5\n" +
                       $"  Severity Level  : {SeverityLevel}/10\n" +
                       $"  Est. Resolution : {EstimatedResolutionHours} hour(s)\n" +
                       $"  Resident        : {AssignedResident.Name} (Acc: {AssignedResident.AccountNumber})";
            }
        }
    }

