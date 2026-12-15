/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}'],
  theme: {
    extend: {
      colors: {
        // Tema-base padrão de uma loja nova (cada loja sobrescreve a cor primária).
        brand: {
          DEFAULT: '#FF7622',
          dark: '#181C2E',
        },
      },
    },
  },
  plugins: [],
};
