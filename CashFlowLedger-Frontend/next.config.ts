import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  output: "standalone",
  cacheComponents: true,
  partialPrefetching: true,
  compiler: {
    styledComponents: true,
  },
};

export default nextConfig;
