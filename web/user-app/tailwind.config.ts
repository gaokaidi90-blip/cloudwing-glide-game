import type { Config } from 'tailwindcss';

// 设计系统：全部颜色走 CSS 变量（app/globals.css），深浅色各一套，无硬编码色值
const config: Config = {
  darkMode: 'class',
  content: [
    './app/**/*.{ts,tsx}',
    './components/**/*.{ts,tsx}',
    './lib/**/*.{ts,tsx}',
  ],
  theme: {
    extend: {
      colors: {
        bg: 'var(--color-bg)',
        surface: 'var(--color-surface)',
        'surface-2': 'var(--color-surface-2)',
        border: 'var(--color-border)',
        fg: 'var(--color-fg)',
        'fg-muted': 'var(--color-fg-muted)',
        primary: 'var(--color-primary)',
        accent: 'var(--color-accent)',
        warning: 'var(--color-warning)',
        success: 'var(--color-success)',
        series: 'var(--color-series)',
      },
      fontFamily: {
        sans: ['-apple-system', 'PingFang SC', '"Microsoft YaHei"', '"Noto Sans SC"', 'sans-serif'],
        // 所有数字（分数、时长、名次）统一等宽字体
        mono: ['ui-monospace', 'SFMono-Regular', 'Consolas', '"JetBrains Mono"', 'monospace'],
      },
      borderRadius: {
        card: 'var(--radius-card)',
        pill: 'var(--radius-pill)',
      },
      boxShadow: {
        card: 'var(--shadow-card)',
      },
      screens: {
        xs: '375px',
        md: '768px',
        lg: '1280px',
        xl: '1600px',
      },
    },
  },
  plugins: [],
};
export default config;
