using BrillouinRecommendation.Models;

namespace BrillouinRecommendation.Data;

internal static class Catalog
{
    internal static ProcessingMethod[] Build() =>
    [
        new ProcessingMethod
        {
            Name = "Gaussian Filtering",
            Description = "A denoising method based on Gaussian smoothing.",
            Category = "denoising",
            Tags = ["gaussian", "smoothing", "microscopy"],
            SupportedDimensions = [2, 3],
            SupportedNoiseTypes = ["gaussian"],
            Parameters = new() { ["sigma"] = "1.0", ["kernelSize"] = "3" }
        },
        new ProcessingMethod
        {
            Name = "Median Filtering",
            Description = "A denoising method based on the median of neighboring pixel values.",
            Category = "denoising",
            Tags = ["median", "impulse-noise", "microscopy"],
            SupportedDimensions = [2, 3],
            SupportedNoiseTypes = ["impulse"],
            Parameters = new() { ["kernelSize"] = "3" }
        },
        new ProcessingMethod
        {
            Name = "Non-Local Means",
            Description = "A patch-based denoising method using similarities between image regions.",
            Category = "denoising",
            Tags = ["non-local", "patch-based", "denoising"],
            SupportedDimensions = [2, 3],
            SupportedNoiseTypes = ["gaussian"],
            Parameters = new() { ["filterStrength"] = "0.1", ["patchSize"] = "3", ["searchWindow"] = "7" }
        },
        new ProcessingMethod
        {
            Name = "Bilateral Filtering",
            Description = "An edge-preserving smoothing method using spatial and intensity differences.",
            Category = "denoising",
            Tags = ["bilateral", "edge-preserving", "smoothing"],
            SupportedDimensions = [2],
            SupportedNoiseTypes = ["gaussian"],
            Parameters = new() { ["sigmaSpatial"] = "2.0", ["sigmaRange"] = "0.1" }
        },
        new ProcessingMethod
        {
            Name = "Contrast Stretching",
            Description = "An enhancement method that rescales the image intensity range.",
            Category = "enhancement",
            Tags = ["contrast", "intensity", "enhancement"],
            SupportedDimensions = [2, 3],
            SupportedNoiseTypes = [],
            Parameters = new() { ["lowerPercentile"] = "1", ["upperPercentile"] = "99" }
        },
        new ProcessingMethod
        {
            Name = "Richardson-Lucy Deconvolution",
            Description = "An iterative image reconstruction method based on a point spread function.",
            Category = "reconstruction",
            Tags = ["deconvolution", "iterative", "reconstruction"],
            SupportedDimensions = [2, 3],
            SupportedNoiseTypes = ["poisson"],
            Parameters = new() { ["iterations"] = "20" }
        }
    ];
}

