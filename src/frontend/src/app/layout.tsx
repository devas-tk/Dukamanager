import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "Dukamanager",
  description: "Retail shop management for Kenyan businesses."
};

export default function RootLayout({
  children
}: Readonly<{ children: React.ReactNode }>) {
  return (
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}
