import { expect, test } from "vitest";
import { render, screen } from "@testing-library/react";
import { App } from "./App";
test("renders the supplied catalog heading", () => {
  render(<App title="New arrivals" />);
  expect(screen.getByRole("heading", { level: 1, name: "New arrivals" })).toBeTruthy();
});