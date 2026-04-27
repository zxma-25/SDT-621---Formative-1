using System;
using System.Collections.Generic;
using System.Text;

namespace EmfuleniMunicipality
{
 
    // Processes service requests, calculates urgency scores, and generates reports.
    
    public class UtilitiesManager
    {
    
        public double CalculateUrgencyScore(ServiceRequest request)
        {
            double score = (request.PriorityLevel * 2.0)
                         + (request.SeverityLevel * 1.5)
                         + (request.AssignedResident.MonthlyUtilityUsage / 100.0)
                         - (request.EstimatedResolutionHours * 0.5);

            return Math.Round(score, 2);
        }

  
        // Report for a single processed request
        
        public void GenerateReport(ServiceRequest request)
        {
            double urgency = CalculateUrgencyScore(request);

            PrintDivider('=', 60);
            Console.WriteLine("         SERVICE REQUEST REPORT — EMFULENI MUNICIPALITY");
            PrintDivider('=', 60);

            Console.WriteLine("\n[ RESIDENT DETAILS ]");
            Console.WriteLine(request.AssignedResident);

            Console.WriteLine("\n[ REQUEST DETAILS ]");
            Console.WriteLine(request);

            Console.WriteLine("\n[ URGENCY ASSESSMENT ]");
            Console.WriteLine($"  Urgency Score   : {urgency:F2}");
            Console.WriteLine($"  Status          : PROCESSED");

            PrintDivider('-', 60);
            Console.WriteLine();
        }

      
        // Summary after all requests have been processed
       
        public void GenerateSummary(List<ServiceRequest> processedRequests)
        {
            if (processedRequests.Count == 0)
            {
                Console.WriteLine("\nNo requests were processed.");
                return;
            }

            PrintDivider('*', 60);
            Console.WriteLine("              PROCESSING SUMMARY — ALL RESOLVED REQUESTS");
            PrintDivider('*', 60);

            ServiceRequest? highestRequest = null;
            double highestScore = double.MinValue;

            foreach (var req in processedRequests)
            {
                double score = CalculateUrgencyScore(req);

                Console.WriteLine($"\n  [REQ-{req.RequestId:D3}]  {req.RequestType,-25}  " +
                                  $"Urgency: {score,6:F2}  |  Resident: {req.AssignedResident.Name}");

                if (score > highestScore)
                {
                    highestScore = score;
                    highestRequest = req;
                }
            }

            PrintDivider('-', 60);
            Console.WriteLine($"\n  Total Requests Resolved : {processedRequests.Count}");

            if (highestRequest != null)
            {
                Console.WriteLine($"\n  ★  HIGHEST URGENCY REQUEST  ★");
                Console.WriteLine($"     Request ID   : {highestRequest.RequestId}");
                Console.WriteLine($"     Type         : {highestRequest.RequestType}");
                Console.WriteLine($"     Resident     : {highestRequest.AssignedResident.Name}");
                Console.WriteLine($"     Urgency Score: {highestScore:F2}");
            }

            PrintDivider('*', 60);
            Console.WriteLine();
        }

        
        // Helper
        
        private static void PrintDivider(char ch, int length)
        {
            Console.WriteLine(new string(ch, length));
        }
    }
}
