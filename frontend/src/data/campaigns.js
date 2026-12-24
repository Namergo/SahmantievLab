export const campaigns = [
  {
    id: 1,
    name: 'Осенняя рекламная кампания'
  },
  {
    id: 2,
    name: 'Продвижение новых фильмов'
  }
]

export function getCampaignName(campaignId) {
  const campaign = campaigns.find(
    item => item.id === Number(campaignId)
  )

  return campaign
    ? campaign.name
    : `Неизвестная кампания (ID ${campaignId})`
}