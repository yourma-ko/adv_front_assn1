import { Method, Rating } from './models';

export function upsertRating(rows: readonly Rating[], saved: Rating): Rating[] {
  return [saved, ...rows.filter(row => row.methodId !== saved.methodId)];
}

export function summarize(methods: readonly Method[], ratings: readonly Rating[]) {
  const byId = new Map(ratings.map(r => [r.methodId, r.rating]));
  const current = methods.filter(m => byId.has(m.id));
  const average = current.length
    ? current.reduce((total, method) => total + byId.get(method.id)!, 0) / current.length
    : null;
  const categories = [...new Set(methods.map(m => m.category))].sort().map(name => {
    const total = methods.filter(m => m.category === name).length;
    const count = current.filter(m => m.category === name).length;
    return { name, count, total, percent: Math.round(count / total * 100) };
  });
  return { byId, average, categories, rated: current.length, remaining: methods.length - current.length };
}

export function filterMethods(methods: readonly Method[], query: string, category: string, dimension: number) {
  const term = query.toLowerCase().trim();
  return methods.filter(method =>
    (!category || method.category === category) &&
    (!dimension || method.supportedDimensions.includes(dimension)) &&
    [method.name, ...method.tags, ...method.supportedNoiseTypes].some(value => value.toLowerCase().includes(term))
  );
}
