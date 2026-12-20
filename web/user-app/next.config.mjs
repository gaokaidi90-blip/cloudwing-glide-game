/** @type {import('next').NextConfig} */
const nextConfig = {
  reactStrictMode: true,
  images: {
    // 本地素材目录（generated-images），生产环境替换为 CDN
    remotePatterns: [{ protocol: 'https', hostname: '**' }],
  },
};
export default nextConfig;
