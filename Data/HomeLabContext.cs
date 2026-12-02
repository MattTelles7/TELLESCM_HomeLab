using HomeLab.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeLab.Data;

public class HomeLabContext(DbContextOptions<HomeLabContext> options) : DbContext(options)
{
    public DbSet<LabService> Services => Set<LabService>();
    public DbSet<ServiceCategory> Categories => Set<ServiceCategory>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var categories = model.Entity<ServiceCategory>();
        categories.Property(c => c.Name).HasMaxLength(60);
        categories.HasIndex(c => c.Name).IsUnique();
        categories.HasData(
            new ServiceCategory { Id = 1, Name = "Games" },
            new ServiceCategory { Id = 2, Name = "Storage & media" },
            new ServiceCategory { Id = 3, Name = "Infrastructure" },
            new ServiceCategory { Id = 4, Name = "Automation" });

        var services = model.Entity<LabService>();
        services.Property(s => s.Name).HasMaxLength(80);
        services.Property(s => s.Purpose).HasMaxLength(300);
        services.HasIndex(s => s.Name).IsUnique();
        services.HasData(
            Service(1, 1, "Paper", "Runs a Minecraft Java world and its server-side plugins."),
            Service(2, 1, "AMP", "Gives a game host a web interface for managing server instances."),
            Service(3, 2, "Immich", "Organizes photos and videos in a library you host."),
            Service(4, 2, "TrueNAS", "Manages storage and shares files with other systems."),
            Service(5, 2, "Jellyfin", "Streams a personal media collection to household devices."),
            Service(6, 3, "Proxmox VE", "Divides a physical machine into virtual machines and containers."),
            Service(7, 3, "Grafana", "Plots collected measurements so changes are easier to spot."),
            Service(8, 4, "Home Assistant", "Connects device states, timers, and household notifications."),
            Service(9, 4, "MQTT broker", "Passes messages such as a smart plug’s power reading between devices and services."),
            Service(10, 4, "n8n", "Connects services into workflows, such as routing a completed task to a notification."),
            Service(11, 4, "Hermes Agent", "An AI assistant to explore for tasks such as summarizing a maintenance log."),
            Service(12, 3, "UniFi Network", "Configures VLANs and firewall rules for trusted clients, guests, servers, and IoT devices."),
            Service(13, 3, "NGINX Proxy Manager", "Routes web requests by hostname to internal services and manages TLS certificates."),
            Service(14, 1, "TeamSpeak", "Hosts voice channels independently of the Minecraft server process."),
            Service(15, 3, "Jupyter Notebook", "Runs Python notebooks for examining measurements such as idle power draw."),
            Service(16, 3, "InfluxDB", "Stores timestamped readings so Grafana can plot watts across a complete appliance cycle."));

        var notes = model.Entity<FieldNote>();
        notes.Property(n => n.Title).HasMaxLength(80);
        notes.Property(n => n.Action).HasMaxLength(50);
        notes.HasIndex(n => n.Action).IsUnique();
        notes.HasData(
            new FieldNote { Id = 1, Action = "GameServers", Title = "Game servers" },
            new FieldNote { Id = 2, Action = "Index", Title = "Hosting & networking" },
            new FieldNote { Id = 3, Action = "MediaServers", Title = "Media & storage" },
            new FieldNote { Id = 4, Action = "SmartHome", Title = "Automation" });

        var links = model.Entity<ServiceNote>();
        links.HasKey(l => new { l.LabServiceId, l.FieldNoteId });
        links.HasData(
            Link(1, 1), Link(2, 1), Link(3, 2), Link(3, 3), Link(4, 2), Link(4, 3),
            Link(5, 3), Link(6, 2), Link(7, 1), Link(7, 4), Link(8, 4), Link(9, 4),
            Link(10, 4), Link(11, 2), Link(12, 2), Link(13, 2), Link(14, 1), Link(15, 2), Link(16, 4));
    }

    private static LabService Service(int id, int category, string name, string purpose) =>
        new() { Id = id, ServiceCategoryId = category, Name = name, Purpose = purpose };

    private static ServiceNote Link(int service, int note) =>
        new() { LabServiceId = service, FieldNoteId = note };
}
