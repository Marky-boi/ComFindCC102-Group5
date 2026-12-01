namespace ComFind.Api.Services;

public class HardwareFilterService
{
    private readonly string[] _hardwareKeywords =
    {
        // Computer components
        "cpu", "processor", "gpu", "graphics card",
        "video card", "motherboard", "ram", "memory",
        "ssd", "hdd", "hard drive", "storage",
        "power supply", "psu", "pc case", "computer case",
        "cooler", "cooling system", "cpu cooler",
        "liquid cooler", "thermal paste", "fan", "heatsink",
        "sound card", "network card", "rom",

        // Computer peripherals
        "keyboard", "mouse", "monitor", "headset",
        "headphones", "webcam", "speaker", "microphone",
        "mic", "mousepad", "mouse pad", "joystick",
        "game controller",

        // Other PC hardware terms
        "pc build", "computer parts", "pc parts",
        "gaming pc", "desktop pc", "laptop",
        "intel", "amd", "nvidia", "radeon",
        "geforce", "ryzen", "core i3", "core i5",
        "core i7", "core i9", "rtx", "gtx", "vga",
        "pci express", "nvme", "usb", "hdmi",
        "displayport", "thunderbolt"
    };

    public bool IsHardwareRelated(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return false;
        }

        string normalizedQuery = query.ToLowerInvariant().Trim();

        // Reject automotive-related searches
        string[] excludedKeywords =
        {
            "ram truck",
            "ram trucks",
            "dodge ram",
            "ram pickup",
            "ram 1500",
            "ram 2500",
            "ram 3500"
        };

        if (excludedKeywords.Any(keyword =>
            normalizedQuery.Contains(keyword)))
        {
            return false;
        }

        // Check hardware-related keywords
        return _hardwareKeywords.Any(keyword =>
            normalizedQuery.Contains(keyword));
    }
}
