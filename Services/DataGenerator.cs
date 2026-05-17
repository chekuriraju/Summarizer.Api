using Bogus;
using Summarizer.Api.Models;

namespace Summarizer.Api.Services;

public static class DataGenerator
{
    private static readonly Faker _faker = new("en");
    
    public static string Generate(NotificationSource source) => source switch
    {
        NotificationSource.Sms => string.Join("\n", Enumerable.Range(1, 3).Select(_ => 
        {
            var dev = _faker.Name.FullName();
            var tech = _faker.PickRandom("Kubernetes", "Azure", "PostgreSQL", "React", "Terraform");
            var issue = _faker.PickRandom("latency spike", "pod crash", "DB deadlock", "CI failure");
            return $"From: {dev} [TechOps]\nMessage: Critical alert in {tech}: {issue} detected. Please investigate.";
        })),

        NotificationSource.Email => string.Join("\n\n---\n\n", Enumerable.Range(1, 2).Select(_ => 
        {
            var sender = _faker.Name.FullName();
            var service = _faker.PickRandom("API Gateway", "Auth Service", "Billing Engine");
            return $"From: {sender} <{_faker.Internet.Email(sender.Replace(" ", "."))}>\nSubject: Production Incident: {service} Service Interruption\nBody: We are tracking an anomaly in {service} affecting latency. Initial investigation points to resource exhaustion in the container cluster. Rolling back to previous deployment v{_faker.System.Semver()}.";
        })),

        NotificationSource.InApp => string.Join("\n", Enumerable.Range(1, 3).Select(_ => 
        {
            var component = _faker.PickRandom("LoadBalancer", "RedisCache", "MainDB");
            var status = _faker.PickRandom("WARN", "CRIT", "INFO");
            return $"[{status}] {component} health check failed at {DateTime.Now:HH:mm:ss}. Threshold exceeded: {_faker.Random.Number(80, 99)}% utilization.";
        })),

        _ => string.Join("\n", Enumerable.Range(1, 4).Select(_ => 
        {
            var user = _faker.Name.FirstName();
            var topic = _faker.PickRandom("PR Review", "Architecture design", "Database migration", "Security audit");
            return $"{user} [Slack]: Quick question regarding the {topic}. Can we discuss the implementation plan before merging?";
        }))
    };
}
